import React from "react";
import { connect } from "react-redux";
import { allSharedComponents, UTCToDateTimeFormat } from "../../../../shared";

//You can extract any shared component needed from here.
const { ReactTableWithoutPagination } = allSharedComponents;

const AllCommentsTab = (props) => {
  const gridConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: false,
  };

  const tableHeaders = [
    {
      id: "author",
      Header: "all_comment_author",
      accessor: "author",
    },
    {
      id: "timeStamp",
      Header: "all_comment_date_and_time",
      accessor: "timeStamp",
      Cell: ({ value }) => (value ? UTCToDateTimeFormat(value) : ""),
    },
    {
      id: "comment",
      Header: "all_comment_comment",
      accessor: "comment",
    },
  ];

  return (
    <div className="role-card p-2 DetailedViewTable">
      <ReactTableWithoutPagination
        columns={[...tableHeaders]}
        data={[...props.messagesAllComments]}
        tableConfiguration={gridConfiguration}
      />
    </div>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  messagesAllComments: state.allMessages.messagesAllComments,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({});
// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(AllCommentsTab);
