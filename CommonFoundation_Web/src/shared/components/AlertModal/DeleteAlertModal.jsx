import React from "react";
import classNames from "classnames";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Button, ButtonToolbar, Modal } from "reactstrap";

const DeleteAlertModal = (props) => {
  const { t } = useTranslation("common");

  const modalClass = classNames({
    "modal-dialog--colored": false,
    "modal-dialog--header": false,
  });

  const spinner = React.useCallback(
    (type) => props.spinnerActions.findIndex((f) => f === type),
    // eslint-disable-next-line
    [props.spinnerActions]
  );

  return (
    <div>
      <Modal
        isOpen={props.modal}
        toggle={props.toggle}
        modalClassName="ltr-support"
        className={`modal-dialog--danger ${modalClass}`}
        size="sm"
        backdrop="static"
      >
        <div className="modal__header">
          <button
            className="lnr lnr-cross modal__close-btn"
            type="button"
            onClick={() => {
              props.toggle();
            }}
          />
          <span className="lnr lnr-cross-circle modal__title-icon" />
          <h4 className="text-modal  modal__title">{t("stop!")}</h4>
        </div>
        <div className="modal__body">{props.message}</div>
        <ButtonToolbar className="modal__footer tabs_spinner">
          <Button
            className="btn btn-sm"
            onClick={() => {
              props.toggle();
            }}
          >
            {t("cancel")}
          </Button>
          {spinner("DELETE_CONTACT") > -1 ? (
            <div className="text-center mr-4">
              <div className="spinner">
                <LoadingIcon />
              </div>
            </div>
          ) : (
            <Button
              className="btn btn-danger btn-sm"
              outline={false}
              color="danger"
              onClick={() => {
                props.function();
              }}
            >
              {t("ok")}
            </Button>
          )}
        </ButtonToolbar>
      </Modal>
    </div>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
});

// mapping action and store the function via props
export default connect(mapStateToProps)(DeleteAlertModal);
