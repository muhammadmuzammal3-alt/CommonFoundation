import React from "react";
import {
  Pagination,
  PaginationItem,
  PaginationLink,
  FormGroup,
  Input,
} from "reactstrap";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { systemActions } from "../../../../redux/actions";
import ChevronDoubleLeftIcon from "mdi-react/ChevronDoubleLeftIcon";
import ChevronDoubleRightIcon from "mdi-react/ChevronDoubleRightIcon";
import { setItemToStorage } from "../../../../system";

const ReactTablePagination = (props) => {
  const { t } = useTranslation("common");
  const {
    dataLength,
    page,
    gotoPage,
    canPreviousPage,
    pageOptions,
    pageSize,
    pageIndex,
    previousPage,
    nextPage,
    canNextPage,
    setPageSize,
    manualPageSize,
    fetchData,
    sortBy,
  } = props;

  const arrayPageIndex =
    pageIndex - 2 < 0
      ? pageOptions.slice(0, pageIndex + 3)
      : pageOptions.slice(pageIndex - 2, pageIndex + 3);

  function Refresh() {
    const index = pageIndex ? pageIndex + 1 : 1;
    fetchData({ index, pageSize, sortBy });
  }

  return (
    <Pagination className="pagination" dir="ltr">
      <div className="pagination">
        <PaginationLink
          className="pagination__link pagination__link--arrow"
          type="button"
          onClick={() => gotoPage(0)}
          disabled={!canPreviousPage}
        >
          <ChevronDoubleLeftIcon className="pagination__link-icon" />
        </PaginationLink>
        <PaginationLink
          className="pagination__link pagination__link--arrow"
          type="button"
          onClick={previousPage}
          disabled={!canPreviousPage}
        >
          <ChevronLeftIcon className="pagination__link-icon" />
        </PaginationLink>
        {arrayPageIndex.map((i) => (
          <PaginationItem
            className="pagination__item"
            active={pageIndex === i}
            key={i}
          >
            <PaginationLink
              key={i}
              className="pagination__link"
              type="button"
              onClick={() => gotoPage(i)}
            >
              {i + 1}
            </PaginationLink>
          </PaginationItem>
        ))}
        <PaginationItem className="pagination__item">
          <PaginationLink
            className="pagination__link pagination__link--arrow"
            type="button"
            onClick={nextPage}
            disabled={!canNextPage}
          >
            <ChevronRightIcon className="pagination__link-icon" />
          </PaginationLink>
        </PaginationItem>
        <PaginationItem className="pagination__item">
          <PaginationLink
            className="pagination__link pagination__link--arrow"
            type="button"
            onClick={() => gotoPage(pageOptions.length - 1)}
            disabled={!canNextPage}
          >
            <ChevronDoubleRightIcon className="pagination__link-icon" />
          </PaginationLink>
        </PaginationItem>
        <PaginationItem className="pagination__item pagination-info">
          {t("showing")} {pageSize * pageIndex + 1} {t("to")}{" "}
          {pageSize * pageIndex + page.length} {t("of")} {dataLength}
        </PaginationItem>
        {manualPageSize.length > 1 && (
          <PaginationItem className="pagination__item">
            <FormGroup className="pagination__select-form mr-3">
              <Input
                className="pagination__item pagination-info"
                type="select"
                name="select"
                id="exampleSelect"
                value={pageSize}
                onChange={(event) => {
                  setPageSize(Number(event.target.value));
                  setItemToStorage("pageSize", Number(event.target.value));
                  props.updatePageSize(props.userId, { pageSize: Number(event.target.value) });
                }}
              >
                {manualPageSize.map((item) => (
                  <option
                    className="pagination__item pagination__item-option"
                    key={item}
                    value={item}
                  >
                    {t("show")} {item}
                  </option>
                ))}
              </Input>
            </FormGroup>
          </PaginationItem>
        )}
        <PaginationItem className="pagination__item">
          <FormGroup className="pagination__select-form ml-0">
            <i
              className="fas fa-sync-alt pagination__item pagination-info cursor_pointer"
              style={{ padding: "9px" }}
              onClick={() => Refresh()}
            ></i>
          </FormGroup>
        </PaginationItem>
      </div>
    </Pagination>
  );
};

ReactTablePagination.defaultProps = {
  manualPageSize: [5, 10, 20, 50, 100, 200, 500, 1000],
};

const mapStateToProps = (state) => ({
  userId: state.authentication.userId,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  updatePageSize: (id, data) =>
    dispatch(systemActions.setPreferredLocale(id, data)),
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(ReactTablePagination);
